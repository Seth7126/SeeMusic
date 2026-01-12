using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x02000140 RID: 320
	public class ResolveEventArgs : EventArgs
	{
		// Token: 0x0600103F RID: 4159 RVA: 0x000621C4 File Offset: 0x000603C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1241998, RefRangeEnd = 1241999, XrefRangeStart = 1241993, XrefRangeEnd = 1241998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResolveEventArgs(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResolveEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveEventArgs.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x00062228 File Offset: 0x00060428
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1242005, RefRangeEnd = 1242006, XrefRangeStart = 1241999, XrefRangeEnd = 1242005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResolveEventArgs(string name, Assembly requestingAssembly)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResolveEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(requestingAssembly);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveEventArgs.NativeMethodInfoPtr__ctor_Public_Void_String_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x000622A4 File Offset: 0x000604A4
		// Note: this type is marked as 'beforefieldinit'.
		static ResolveEventArgs()
		{
			Il2CppClassPointerStore<ResolveEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ResolveEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResolveEventArgs>.NativeClassPtr);
			ResolveEventArgs.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveEventArgs>.NativeClassPtr, "<Name>k__BackingField");
			ResolveEventArgs.NativeFieldInfoPtr_field_Private_Assembly_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveEventArgs>.NativeClassPtr, "<RequestingAssembly>k__BackingField");
			ResolveEventArgs.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveEventArgs>.NativeClassPtr, 100665802);
			ResolveEventArgs.NativeMethodInfoPtr__ctor_Public_Void_String_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveEventArgs>.NativeClassPtr, 100665803);
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x000328E4 File Offset: 0x00030AE4
		public ResolveEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x00062324 File Offset: 0x00060524
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x0006234D File Offset: 0x0006054D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveEventArgs.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveEventArgs.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x00062374 File Offset: 0x00060574
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x000623A8 File Offset: 0x000605A8
		public unsafe Assembly field_Private_Assembly_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveEventArgs.NativeFieldInfoPtr_field_Private_Assembly_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveEventArgs.NativeFieldInfoPtr_field_Private_Assembly_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EDA RID: 3802
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000EDB RID: 3803
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Assembly_0;

		// Token: 0x04000EDC RID: 3804
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000EDD RID: 3805
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Assembly_0;
	}
}
