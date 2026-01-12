using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004EA RID: 1258
	public sealed class BinaryAssemblyInfo : Object
	{
		// Token: 0x06003C59 RID: 15449 RVA: 0x0014C918 File Offset: 0x0014AB18
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryAssemblyInfo(string assemblyString)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryAssemblyInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x0014C97C File Offset: 0x0014AB7C
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryAssemblyInfo(string assemblyString, Assembly assembly)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryAssemblyInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x0014C9F8 File Offset: 0x0014ABF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329558, XrefRangeEnd = 1329565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly GetAssembly()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryAssemblyInfo.NativeMethodInfoPtr_GetAssembly_Internal_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x0014CA50 File Offset: 0x0014AC50
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryAssemblyInfo()
		{
			Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryAssemblyInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr);
			BinaryAssemblyInfo.NativeFieldInfoPtr_assemblyString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr, "assemblyString");
			BinaryAssemblyInfo.NativeFieldInfoPtr_assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr, "assembly");
			BinaryAssemblyInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr, 100671619);
			BinaryAssemblyInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr, 100671620);
			BinaryAssemblyInfo.NativeMethodInfoPtr_GetAssembly_Internal_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryAssemblyInfo>.NativeClassPtr, 100671621);
		}

		// Token: 0x06003C5D RID: 15453 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryAssemblyInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06003C5E RID: 15454 RVA: 0x0014CAE4 File Offset: 0x0014ACE4
		// (set) Token: 0x06003C5F RID: 15455 RVA: 0x0014CB0D File Offset: 0x0014AD0D
		public unsafe string assemblyString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryAssemblyInfo.NativeFieldInfoPtr_assemblyString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryAssemblyInfo.NativeFieldInfoPtr_assemblyString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06003C60 RID: 15456 RVA: 0x0014CB34 File Offset: 0x0014AD34
		// (set) Token: 0x06003C61 RID: 15457 RVA: 0x0014CB68 File Offset: 0x0014AD68
		public unsafe Assembly assembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryAssemblyInfo.NativeFieldInfoPtr_assembly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryAssemblyInfo.NativeFieldInfoPtr_assembly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003380 RID: 13184
		private static readonly IntPtr NativeFieldInfoPtr_assemblyString;

		// Token: 0x04003381 RID: 13185
		private static readonly IntPtr NativeFieldInfoPtr_assembly;

		// Token: 0x04003382 RID: 13186
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x04003383 RID: 13187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Assembly_0;

		// Token: 0x04003384 RID: 13188
		private static readonly IntPtr NativeMethodInfoPtr_GetAssembly_Internal_Assembly_0;
	}
}
